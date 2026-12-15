'use client';
import {createContext,useContext,useEffect,useRef,useState,type CSSProperties,type HTMLAttributes,type ReactNode} from 'react';
import {Pause,Play,type LucideIcon} from 'lucide-react';

const MotionContext=createContext({enabled:true,reduced:false,paused:false,toggle:()=>{}});
const integer=new Intl.NumberFormat('pt-BR');
const currency=new Intl.NumberFormat('pt-BR',{style:'currency',currency:'BRL',maximumFractionDigits:0});
const format=(value:number,kind:'integer'|'currency')=>(kind==='currency'?currency:integer).format(value);
const surfaceSelector='[data-motion-surface],.insight-panel,.hub-journey,.hub-dimensions,.hub-current-action,.hub-snapshot';
const motionSelector=`${surfaceSelector},.motion-loop,.chart-trace,.chart-area,.portfolio-segment,.dimension-meter-fill,.motion-mini-bars i,.revenue-columns rect,.dashboard-hero-art,.workload-chart i span,.execution-segments i`;

export function MotionSystem({children}:{children:ReactNode}) {
  const [paused,setPaused]=useState(false),[reduced,setReduced]=useState(false),[hidden,setHidden]=useState(false),[ready,setReady]=useState(false);
  const root=useRef<HTMLDivElement>(null);const enabled=!paused&&!reduced&&!hidden&&ready;
  useEffect(()=>{
    const entrance=root.current?.querySelector<HTMLElement>('.hub-frame');
    if(!entrance){setReady(true);return;}
    const sync=()=>setReady(entrance.dataset.entrance==='ready');sync();
    const observer=new MutationObserver(sync);observer.observe(entrance,{attributes:true,attributeFilter:['data-entrance']});
    return ()=>observer.disconnect();
  },[]);
  useEffect(()=>{
    const preference=matchMedia('(prefers-reduced-motion: reduce)');
    const change=()=>setReduced(preference.matches),visibility=()=>setHidden(document.hidden);
    change();visibility();preference.addEventListener('change',change);document.addEventListener('visibilitychange',visibility);
    return ()=>{preference.removeEventListener('change',change);document.removeEventListener('visibilitychange',visibility);};
  },[]);
  useEffect(()=>{
    const container=root.current;if(!container||!('IntersectionObserver' in window)) return;
    const style=getComputedStyle(container),duration=parseFloat(style.getPropertyValue('--motion-enter'))||560,stagger=parseFloat(style.getPropertyValue('--motion-stagger'))||45,easing=style.getPropertyValue('--motion-ease').trim()||'cubic-bezier(.22,1,.36,1)';
    const observed=new Set<HTMLElement>(),seen=new WeakSet<HTMLElement>(),animations=new Map<HTMLElement,Animation>();let frame=0;
    const observer=new IntersectionObserver(entries=>{
      for(const entry of entries){const node=entry.target as HTMLElement;node.dataset.motionVisible=entry.isIntersecting?'visible':'offscreen';
        if(!entry.isIntersecting){animations.get(node)?.cancel();animations.delete(node);continue;}
        if(enabled&&!seen.has(node)&&node.animate&&node.matches(surfaceSelector)){seen.add(node);const order=Number(node.dataset.motionOrder??0)%5;
          const animation=node.animate([{opacity:.2,translate:'0 16px'},{opacity:1,translate:'0 0'}],{duration,delay:order*stagger,easing});
          animations.set(node,animation);void animation.finished.then(()=>animations.delete(node),()=>undefined);
        }
      }
    },{threshold:.04});
    const sync=()=>{
      frame=0;for(const node of observed)if(!container.contains(node)){observer.unobserve(node);animations.get(node)?.cancel();animations.delete(node);observed.delete(node);}
      container.querySelectorAll<HTMLElement>(motionSelector).forEach(node=>{if(!observed.has(node)){observed.add(node);observer.observe(node);}});
    };
    sync();const changes=new MutationObserver(()=>{if(!frame)frame=requestAnimationFrame(sync);});changes.observe(container,{childList:true,subtree:true});
    return ()=>{cancelAnimationFrame(frame);changes.disconnect();observer.disconnect();animations.forEach(animation=>animation.cancel());};
  },[enabled]);
  return <MotionContext.Provider value={{enabled,reduced,paused,toggle:()=>setPaused(value=>!value)}}><div ref={root} className="icf-motion-system" data-motion={enabled?'playing':reduced?'reduced':!ready?'waiting':'paused'}>{children}</div></MotionContext.Provider>;
}

export function MotionControl() {
  const {enabled,reduced,paused,toggle}=useContext(MotionContext);
  return <button type="button" className="motion-control" onClick={toggle} disabled={reduced} title={reduced?'Preferência de movimento reduzido do dispositivo':paused?'Ativar animações':'Pausar animações'} aria-label={reduced?'Movimento reduzido do dispositivo':paused?'Ativar animações':'Pausar animações'}>{enabled?<Pause size={14} aria-hidden="true"/>:<Play size={14} aria-hidden="true"/>}<span>{reduced?'Movimento reduzido':paused?'Ativar motion':'Pausar motion'}</span></button>;
}

export function MotionSurface({children,className='',tone='blue',order=0,...props}:HTMLAttributes<HTMLElement>&{children:ReactNode;tone?:'blue'|'gold'|'cyan'|'violet';order?:number}) {
  const {enabled}=useContext(MotionContext);const glow=useRef<HTMLElement>(null),frame=useRef(0),rect=useRef<DOMRect|null>(null);
  useEffect(()=>()=>cancelAnimationFrame(frame.current),[]);
  return <section {...props} className={`motion-surface ${className}`} data-tone={tone} data-motion-surface data-motion-order={order}
    onPointerEnter={event=>{rect.current=event.currentTarget.getBoundingClientRect();props.onPointerEnter?.(event);}}
    onPointerMove={event=>{if(enabled&&event.pointerType==='mouse'&&rect.current){const x=event.clientX-rect.current.left,y=event.clientY-rect.current.top;cancelAnimationFrame(frame.current);frame.current=requestAnimationFrame(()=>{if(glow.current)glow.current.style.transform=`translate(${x}px,${y}px) translate(-50%,-50%)`;});}props.onPointerMove?.(event);}}>
    <span className="motion-surface-light" aria-hidden="true"><i ref={glow}/></span><div className="motion-surface-content">{children}</div>
  </section>;
}

export function MotionNumber({value,kind='integer'}:{value:number;kind?:'integer'|'currency'}) {
  const ref=useRef<HTMLSpanElement>(null),previous=useRef<number|null>(null);const {enabled}=useContext(MotionContext);const final=format(value,kind);
  useEffect(()=>{
    const node=ref.current;if(!node)return;let frame=0,start:number|null=null;let played=false;
    const write=(text:string)=>{if(node.firstChild)node.firstChild.nodeValue=text;};
    if(!enabled||value===0||previous.current===value||!('IntersectionObserver' in window)||matchMedia('(prefers-reduced-motion: reduce)').matches){write(final);node.dataset.counterActive='false';if(previous.current!==null)previous.current=value;return;}
    const duration=parseFloat(getComputedStyle(node).getPropertyValue('--motion-count'))||900;
    const observer=new IntersectionObserver(entries=>{if(!entries[0].isIntersecting){cancelAnimationFrame(frame);write(final);node.dataset.counterActive='false';return;}if(played)return;played=true;const from=previous.current??0;previous.current=value;
      const tick=(time:number)=>{start??=time;const progress=Math.min(1,(time-start)/duration);write(format(Math.round(from+(value-from)*(1-(1-progress)**3)),kind));node.dataset.counterActive=String(progress<1);if(progress<1)frame=requestAnimationFrame(tick);};frame=requestAnimationFrame(tick);
    },{threshold:.1});observer.observe(node);
    return ()=>{observer.disconnect();cancelAnimationFrame(frame);write(final);node.dataset.counterActive='false';};
  },[value,kind,enabled,final]);
  return <><span ref={ref} aria-hidden="true" className="motion-number">{final}</span><span className="motion-sr-only">{final}</span></>;
}

export function MiniBars({values}:{values:number[]}) {
  const max=Math.max(1,...values);
  return <span className="motion-mini-bars" aria-hidden="true">{values.map((value,index)=><i key={index} style={{'--bar-height':`${100*value/max}%`,'--bar-delay':`${index*55}ms`} as CSSProperties}/>)}</span>;
}

export function MotionStat({label,value,detail,icon:Icon,tone='blue',kind='integer',series,order=0,onOpen}:{label:string;value:number;detail:string;icon:LucideIcon;tone?:'blue'|'gold'|'cyan'|'violet';kind?:'integer'|'currency';series?:number[];order?:number;onOpen?:()=>void}) {
  return <MotionSurface className="motion-stat" tone={tone} order={order}><div className="motion-stat-heading"><span>{label}</span><Icon size={16} aria-hidden="true"/></div><strong><MotionNumber value={value} kind={kind}/></strong><p>{detail}</p>{series&&<MiniBars values={series}/>} {onOpen&&<button type="button" className="motion-stat-link" onClick={onOpen} aria-label={`Abrir ${label}`}>↗</button>}</MotionSurface>;
}
