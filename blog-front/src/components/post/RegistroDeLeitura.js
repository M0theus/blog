'use client';

import { useEffect, useRef } from 'react';

export default function RegistroDeLeitura({ slug }) {
  const ultimoEnviado = useRef(null);

  useEffect(() => {
    if (ultimoEnviado.current === slug) return;
    ultimoEnviado.current = slug;

    const corpo = JSON.stringify({ slug });

    if (navigator.sendBeacon) {
      navigator.sendBeacon('/api/leituras', new Blob([corpo], { type: 'application/json' }));
    } else {
      fetch('/api/leituras', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: corpo,
        keepalive: true,
      }).catch(() => {});
    }
  }, [slug]);

  return null;
}
