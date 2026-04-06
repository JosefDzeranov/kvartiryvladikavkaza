"use client";

import { useEffect, useId, useRef } from "react";

type Point = {
  id: string;
  title: string;
  latitude: number;
  longitude: number;
};

declare global {
  interface Window {
    ymaps: any;
  }
}

export function YandexMap({ points }: { points: Point[] }) {
  const mapId = useId().replace(/:/g, "");
  const initialized = useRef(false);

  useEffect(() => {
    const apiKey = process.env.NEXT_PUBLIC_YANDEX_MAPS_KEY ?? "";
    const scriptId = "yandex-maps-script";

    const initMap = () => {
      if (initialized.current || !window.ymaps) {
        return;
      }

      window.ymaps.ready(() => {
        if (initialized.current) {
          return;
        }

        const center = points.length > 0
          ? [points[0].latitude, points[0].longitude]
          : [43.0246, 44.6819];

        const map = new window.ymaps.Map(mapId, {
          center,
          zoom: 12,
          controls: ["zoomControl", "fullscreenControl"],
        });

        points.forEach((point) => {
          const placemark = new window.ymaps.Placemark(
            [point.latitude, point.longitude],
            { balloonContent: point.title },
            { preset: "islands#blueHomeIcon" },
          );
          map.geoObjects.add(placemark);
        });

        initialized.current = true;
      });
    };

    if (window.ymaps) {
      initMap();
      return;
    }

    const existingScript = document.getElementById(scriptId) as HTMLScriptElement | null;
    if (existingScript) {
      existingScript.addEventListener("load", initMap);
      return () => existingScript.removeEventListener("load", initMap);
    }

    const script = document.createElement("script");
    script.id = scriptId;
    script.src = `https://api-maps.yandex.ru/2.1/?apikey=${apiKey}&lang=ru_RU`;
    script.async = true;
    script.onload = initMap;
    document.body.appendChild(script);

    return () => {
      script.onload = null;
    };
  }, [mapId, points]);

  return <div id={mapId} className="map" />;
}
