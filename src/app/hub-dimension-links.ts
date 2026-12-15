import { BrainCircuit, Compass, Database, Megaphone, MousePointer2, Settings2, Target, type LucideIcon } from 'lucide-react';
import { dimensions, type DimensionId } from '@/lib/mock';

export type DimensionTab = `dimension-${DimensionId}`;

const icons: Record<DimensionId, LucideIcon> = {
  posicionamento: Compass,
  marketing: Megaphone,
  trafego: MousePointer2,
  comercial: Target,
  operacao: Settings2,
  dados: Database,
  inteligencia: BrainCircuit,
};

export const dimensionLinks = dimensions.map(dimension => ({
  ...dimension,
  tab: `dimension-${dimension.id}` as DimensionTab,
  icon: icons[dimension.id],
}));
