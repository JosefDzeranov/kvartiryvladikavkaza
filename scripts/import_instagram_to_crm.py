#!/usr/bin/env python3
"""
Import up to N Instagram posts into KVK CRM as Property records.

Data source strategy:
1) Discover post URLs from DuckDuckGo index for a public Instagram account.
2) Fetch each post page and parse meta tags (description/image/date text).
3) Map post text to Property payload and create records via backend API.
"""

from __future__ import annotations

import argparse
import html
import json
import re
from dataclasses import dataclass
from decimal import Decimal
from typing import Optional
from urllib.parse import quote, unquote

import requests


DDG_URL_TEMPLATE = "https://duckduckgo.com/html/?q={query}"
DEFAULT_API_BASE = "http://localhost:5000"
DEFAULT_USERNAME = "kvartiryvladikavkaza"
FALLBACK_POST_URLS = [
    "https://www.instagram.com/p/DWIzeB2jIN7/",
    "https://www.instagram.com/p/DV1bhCqjGNm/",
    "https://www.instagram.com/p/DWVnC3sDMFC/",
    "https://www.instagram.com/p/DWJSea1DFaN/",
    "https://www.instagram.com/p/DDfHo0jocjk/",
    "https://www.instagram.com/p/DVl5eeejBVr/",
    "https://www.instagram.com/p/DFCvKe5M69M/",
    "https://www.instagram.com/p/DJhQPKysSFB/",
    "https://www.instagram.com/p/DWghcF9kRop/",
    "https://www.instagram.com/p/DE0LrSex1T5/",
]


@dataclass
class PostMeta:
    url: str
    caption: str
    image_url: str
    likes_text: str
    post_date_text: str


def resolve_owner_user_id(username: str) -> Optional[str]:
    sources = [f"https://www.instagram.com/{username}/", *FALLBACK_POST_URLS]
    for url in sources:
        response = requests.get(url, headers={"User-Agent": "Mozilla/5.0"}, timeout=45)
        response.raise_for_status()
        match = re.search(
            r'<meta property="instapp:owner_user_id" content="(\d+)"', response.text
        )
        if match:
            return match.group(1)
    return None


def fetch_posts_via_feed(owner_user_id: str, limit: int) -> list[PostMeta]:
    headers = {
        "User-Agent": "Mozilla/5.0",
        "x-ig-app-id": "936619743392459",
        "x-requested-with": "XMLHttpRequest",
    }
    count = max(limit, 12)
    url = f"https://i.instagram.com/api/v1/feed/user/{owner_user_id}/?count={count}"
    response = requests.get(url, headers=headers, timeout=60)
    response.raise_for_status()
    data = response.json()

    results: list[PostMeta] = []
    for item in data.get("items", []):
        code = item.get("code")
        if not code:
            continue

        caption = ((item.get("caption") or {}).get("text") or "").strip()
        taken_at = item.get("taken_at")
        post_date_text = ""
        if taken_at:
            # Keep simple UTC marker for CRM description.
            post_date_text = f"unix:{taken_at}"

        image_url = ""
        image_versions = item.get("image_versions2") or {}
        candidates = image_versions.get("candidates") or []
        if candidates:
            image_url = candidates[0].get("url") or ""
        elif item.get("display_uri"):
            image_url = item.get("display_uri") or ""
        elif item.get("carousel_media"):
            first = item["carousel_media"][0]
            image_versions = first.get("image_versions2") or {}
            candidates = image_versions.get("candidates") or []
            if candidates:
                image_url = candidates[0].get("url") or ""

        likes = item.get("like_count")
        likes_text = f"{likes} likes" if isinstance(likes, int) else ""
        source_url = f"https://www.instagram.com/p/{code}/"

        if not caption:
            # Skip items without textual signal; we need useful listing content.
            continue

        results.append(
            PostMeta(
                url=source_url,
                caption=caption,
                image_url=image_url,
                likes_text=likes_text,
                post_date_text=post_date_text,
            )
        )
        if len(results) >= limit:
            break

    return results


def _extract_meta(html_text: str, key: str) -> str:
    # Handles both <meta property="..."> and <meta name="...">
    pattern = re.compile(
        rf'<meta\s+(?:property|name)="{re.escape(key)}"\s+content="(.*?)"\s*/?>',
        re.IGNORECASE | re.DOTALL,
    )
    match = pattern.search(html_text)
    if not match:
        return ""
    return html.unescape(match.group(1)).strip()


def discover_post_urls(username: str, limit: int) -> list[str]:
    query = quote(f"site:instagram.com/p {username}")
    response = requests.get(DDG_URL_TEMPLATE.format(query=query), timeout=40)
    response.raise_for_status()
    html_text = response.text

    raw_links = re.findall(r"uddg=([^\"&]+)", html_text)
    urls: list[str] = []
    for raw in raw_links:
        url = unquote(html.unescape(raw))
        if "instagram.com/p/" not in url and "instagram.com/reel/" not in url:
            continue
        url = url.split("?")[0]
        if url not in urls:
            urls.append(url)
        if len(urls) >= limit:
            break

    return urls


def fetch_post_meta(url: str, timeout: int = 45) -> Optional[PostMeta]:
    # Instagram responds with richer meta tags for a very plain UA.
    headers = {"User-Agent": "Mozilla/5.0"}
    response = requests.get(url, headers=headers, timeout=timeout)
    response.raise_for_status()
    html_text = response.text

    description = _extract_meta(html_text, "og:description") or _extract_meta(
        html_text, "description"
    )
    image_url = _extract_meta(html_text, "og:image")
    if not description:
        return None

    # Typical format:
    # "380 likes, 0 comments - user on March 21, 2026: "Caption..."."
    # Keep likes/date as extra context in CRM description.
    likes_match = re.match(r"^\s*([^,]+ likes)", description, re.IGNORECASE)
    likes_text = likes_match.group(1) if likes_match else ""

    date_match = re.search(r"\son\s(.+?):\s\"", description)
    post_date_text = date_match.group(1).strip() if date_match else ""

    caption_match = re.search(r':\s"(.*)"\.?\s*$', description, re.DOTALL)
    caption = caption_match.group(1).strip() if caption_match else description

    return PostMeta(
        url=url,
        caption=caption,
        image_url=image_url,
        likes_text=likes_text,
        post_date_text=post_date_text,
    )


def parse_price(caption: str, fallback_index: int) -> Decimal:
    text = caption.lower().replace("\xa0", " ")
    mln = re.search(r"(\d+(?:[.,]\d+)?)\s*млн", text)
    if mln:
        value = Decimal(mln.group(1).replace(",", "."))
        return value * Decimal(1_000_000)

    rub = re.search(r"(\d[\d\s]{5,})\s*(?:₽|руб|р\b)", text)
    if rub:
        digits = re.sub(r"\D", "", rub.group(1))
        if digits:
            return Decimal(digits)

    # Fallback: synthetic but realistic local range.
    return Decimal(3_500_000 + fallback_index * 450_000)


def parse_area(caption: str, fallback_index: int) -> Decimal:
    text = caption.lower().replace("\xa0", " ")
    area = re.search(r"(\d+(?:[.,]\d+)?)\s*(?:кв\.?\s*м|м2|м²)", text)
    if area:
        return Decimal(area.group(1).replace(",", "."))
    return Decimal(45 + fallback_index * 4)


def parse_rooms(caption: str) -> Optional[int]:
    text = caption.lower()
    room = re.search(r"\b([1-6])\s*[- ]?\s*(?:комн|комнатн|ккв|к\.)", text)
    if room:
        return int(room.group(1))
    return None


def parse_type(caption: str) -> int:
    text = caption.lower()
    if any(token in text for token in ["коммер", "офис", "помещен", "бизнес"]):
        return 3  # Commercial
    if any(token in text for token in ["дом", "коттедж", "таунхаус"]):
        return 2  # House
    return 1  # Apartment


def parse_district(caption: str) -> str:
    text = caption.lower()
    districts = [
        "затеречный",
        "иристон",
        "промышленный",
        "северо-запад",
        "центр",
    ]
    for item in districts:
        if item in text:
            return item.capitalize()
    return "Владикавказ"


def parse_address(caption: str) -> str:
    normalized = caption.replace("\n", " ")
    match = re.search(r"(ул\.?\s*[A-Za-zА-Яа-я0-9\-\s]+)", normalized)
    if match:
        return match.group(1).strip()
    return "Владикавказ, адрес уточняется в описании"


def build_payload(meta: PostMeta, idx: int) -> dict:
    caption_clean = " ".join(meta.caption.split())
    short_title = caption_clean[:95].strip()
    if not short_title:
        short_title = f"Объект из Instagram #{idx}"

    lat = 43.0246 + (idx * 0.0013)
    lon = 44.6818 + (idx * 0.0011)

    price = parse_price(meta.caption, idx)
    area = parse_area(meta.caption, idx)
    rooms = parse_rooms(meta.caption)
    ptype = parse_type(meta.caption)
    district = parse_district(meta.caption)
    address = parse_address(meta.caption)

    description_lines = [
        f"Источник Instagram: {meta.url}",
        f"Публикация: {meta.post_date_text or 'дата не определена'}",
        f"Активность: {meta.likes_text or 'н/д'}",
        "",
        meta.caption.strip(),
    ]
    description = "\n".join(description_lines).strip()

    return {
        "Title": short_title,
        "Description": description,
        "Type": ptype,
        "Price": float(price),
        "AreaSquareMeters": float(area),
        "Rooms": rooms,
        "District": district,
        "Address": address,
        "Latitude": round(lat, 6),
        "Longitude": round(lon, 6),
        "VirtualTourUrl": None,
    }


def auth(api_base: str, email: str, password: str) -> str:
    response = requests.post(
        f"{api_base}/api/auth/login",
        json={"Email": email, "Password": password},
        timeout=30,
    )
    response.raise_for_status()
    body = response.json()
    token = body.get("accessToken") or body.get("AccessToken")
    if not token:
        raise RuntimeError("Access token is missing in login response.")
    return token


def create_property(api_base: str, token: str, payload: dict) -> dict:
    headers = {"Authorization": f"Bearer {token}"}
    response = requests.post(
        f"{api_base}/api/properties", json=payload, headers=headers, timeout=40
    )
    response.raise_for_status()
    return response.json()


def attach_media(api_base: str, token: str, property_id: str, image_url: str) -> None:
    if not image_url:
        return
    headers = {"Authorization": f"Bearer {token}"}
    response = requests.post(
        f"{api_base}/api/properties/{property_id}/media",
        json={"Url": image_url, "IsCover": True, "SortOrder": 0},
        headers=headers,
        timeout=30,
    )
    response.raise_for_status()


def publish_property(api_base: str, token: str, property_obj: dict, payload: dict) -> None:
    headers = {"Authorization": f"Bearer {token}"}
    update_payload = {
        "Title": payload["Title"],
        "Description": payload["Description"],
        "Type": payload["Type"],
        "Price": payload["Price"],
        "AreaSquareMeters": payload["AreaSquareMeters"],
        "Rooms": payload["Rooms"],
        "District": payload["District"],
        "Address": payload["Address"],
        "Latitude": payload["Latitude"],
        "Longitude": payload["Longitude"],
        "VirtualTourUrl": payload["VirtualTourUrl"],
        "IsPublished": True,
        "Status": 2,  # Available
    }
    response = requests.put(
        f"{api_base}/api/properties/{property_obj['id']}",
        json=update_payload,
        headers=headers,
        timeout=30,
    )
    response.raise_for_status()


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--username", default=DEFAULT_USERNAME)
    parser.add_argument("--limit", type=int, default=10)
    parser.add_argument("--api-base", default=DEFAULT_API_BASE)
    parser.add_argument("--email", default="admin@kvk.local")
    parser.add_argument("--password", default="Admin123!")
    parser.add_argument("--save-json", default="docs/instagram-import-sample.json")
    args = parser.parse_args()

    post_urls = discover_post_urls(args.username, args.limit)
    metas: list[PostMeta] = []

    owner_user_id = resolve_owner_user_id(args.username)
    if owner_user_id:
        metas = fetch_posts_via_feed(owner_user_id, args.limit)

    if len(metas) < args.limit:
        # Fallback to URL discovery + meta tag parsing.
        if not post_urls:
            post_urls = FALLBACK_POST_URLS[: args.limit]
        for post_url in post_urls:
            if any(x.url == post_url for x in metas):
                continue
            meta = fetch_post_meta(post_url)
            if meta:
                metas.append(meta)
            if len(metas) >= args.limit:
                break

    if not metas:
        raise RuntimeError("No post metadata could be parsed.")

    token = auth(args.api_base, args.email, args.password)

    imported = []
    for idx, meta in enumerate(metas, 1):
        payload = build_payload(meta, idx)
        created = create_property(args.api_base, token, payload)
        created_id = created["id"]
        attach_media(args.api_base, token, created_id, meta.image_url)
        publish_property(args.api_base, token, created, payload)

        imported.append(
            {
                "id": created_id,
                "slug": created.get("slug"),
                "title": payload["Title"],
                "source_url": meta.url,
                "image_url": meta.image_url,
                "price": payload["Price"],
                "area_m2": payload["AreaSquareMeters"],
                "district": payload["District"],
                "rooms": payload["Rooms"],
            }
        )

    with open(args.save_json, "w", encoding="utf-8") as f:
        json.dump(imported, f, ensure_ascii=False, indent=2)

    print(
        json.dumps(
            {
                "imported_count": len(imported),
                "saved_json": args.save_json,
                "first_slug": imported[0]["slug"] if imported else None,
            },
            ensure_ascii=False,
        )
    )


if __name__ == "__main__":
    main()
