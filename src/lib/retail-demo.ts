import { demoData } from './demo-store';

// Recorte fictício do catálogo nas lojas físicas. A receita mensal geral inclui outros itens.
export const retailPeriods = demoData.retailPeriods;
export const catalog = demoData.retailProducts;
export type Product = typeof catalog[number];
export type SalesMeasure = 'quantity' | 'revenue';
type MonthSales = Record<Product['id'], number>;
const sales: Record<string, readonly MonthSales[]> = demoData.retailSales;
export function productSales(product: Product, unitIds: string[], month: number) {
  const quantity = unitIds.reduce((sum, id) => sum + (sales[id]?.[month]?.[product.id] ?? 0), 0);
  return { quantity, revenue: quantity * product.price };
}
export function hasRetailData(id: string) { return Object.hasOwn(sales, id); }
