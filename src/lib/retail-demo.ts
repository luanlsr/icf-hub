// Recorte fictício do catálogo nas lojas físicas. A receita mensal geral inclui outros itens.
export const retailPeriods = ['Nov/2026', 'Dez/2026'] as const;
export const catalog = [
  { id: 'iphone-16', name: 'iPhone 16', finish: 'Ultramarino', price: 4200, color: '#8da9ff' },
  { id: 'iphone-17', name: 'iPhone 17', finish: 'Verde-sálvia', price: 5800, color: '#8de3c9' },
  { id: 'iphone-16-plus', name: 'iPhone 16 Plus', finish: 'Rosa', price: 4900, color: '#e9a5cd' },
  { id: 'airpods-pro', name: 'AirPods Pro', finish: 'Branco', price: 1250, color: '#f2c85d' },
] as const;
export type Product = typeof catalog[number];
export type SalesMeasure = 'quantity' | 'revenue';
type MonthSales = Record<Product['id'], number>;
const sales: Record<string, readonly MonthSales[]> = {
  headquarters: [
    { 'iphone-16': 8, 'iphone-17': 4, 'iphone-16-plus': 3, 'airpods-pro': 6 },
    { 'iphone-16': 10, 'iphone-17': 5, 'iphone-16-plus': 3, 'airpods-pro': 7 },
  ],
  center: [
    { 'iphone-16': 3, 'iphone-17': 2, 'iphone-16-plus': 2, 'airpods-pro': 3 },
    { 'iphone-16': 4, 'iphone-17': 2, 'iphone-16-plus': 2, 'airpods-pro': 6 },
  ],
  north: [
    { 'iphone-16': 2, 'iphone-17': 1, 'iphone-16-plus': 2, 'airpods-pro': 4 },
    { 'iphone-16': 3, 'iphone-17': 2, 'iphone-16-plus': 1, 'airpods-pro': 3 },
  ],
};
export function productSales(product: Product, unitIds: string[], month: number) {
  const quantity = unitIds.reduce((sum, id) => sum + (sales[id]?.[month]?.[product.id] ?? 0), 0);
  return { quantity, revenue: quantity * product.price };
}
export function hasRetailData(id: string) { return Object.hasOwn(sales, id); }
