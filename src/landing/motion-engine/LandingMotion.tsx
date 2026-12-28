'use client';

import { useEffect } from 'react';
import { ScrollTrigger } from './gsap';
import { startSmoothScroll } from './smooth-scroll';

export function LandingMotion() {
  useEffect(() => {
    const stop = startSmoothScroll();
    let active = true;
    if (document.fonts.status === 'loading') {
      void document.fonts.ready.then(() => {
        if (active) ScrollTrigger.refresh();
      });
    }
    return () => {
      active = false;
      stop();
    };
  }, []);

  return null;
}
