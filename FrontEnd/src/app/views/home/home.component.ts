import { Component, OnInit } from '@angular/core';
import { ProductService } from 'src/app/components/product/product.service';
import { Product } from 'src/app/components/product/product.model';



@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.css']
})
export class HomeComponent implements OnInit {

  totalProdutos: number = 0;
  produtosVencendo: number = 0;
  baixoEstoque: number = 0;
  categoriasAtivas: number = 0;

  products: Product[] = [];
  displayedColumns: string[] = ['codigo', 'nome', 'quantidade', 'vencimento'];

  // Chart 1: Products per Category (Bar)
  public barChartOptions: any = {
    responsive: true,
    maintainAspectRatio: false, // Fill container
  };
  public barChartLabels: any[] = [];
  public barChartType: any = 'bar';
  public barChartLegend = true;
  public barChartPlugins: any[] = [];
  public barChartData: any[] = [
    { data: [], label: 'Produtos por Categoria', backgroundColor: '#3f51b5', hoverBackgroundColor: '#303f9f' }
  ];

  // Chart 2: Stock Status (Doughnut - "3D style")
  public pieChartOptions: any = {
    responsive: true,
    maintainAspectRatio: false, // Fill container
  };
  public pieChartLabels: any[] = ['Estoque Normal', 'Baixo Estoque', 'A Vencer'];
  public pieChartData: any[] = [0, 0, 0];
  public pieChartType: any = 'doughnut'; // Changed to doughnut for modern look
  public pieChartLegend = true;
  public pieChartPlugins: any[] = [];
  public pieChartColors: any[] = [
    { backgroundColor: ['#4caf50', '#ff9800', '#f44336'] }
  ];

  constructor(private productService: ProductService) { }

  ngOnInit(): void {
    this.productService.read().subscribe(products => {
      this.products = products.reverse().slice(0, 5);
      this.totalProdutos = products.length;
      this.calcularMetricas(products);
      this.updateCharts(products);
    });
  }

  calcularMetricas(products: Product[]): void {
    const hoje = new Date();
    const trintaDias = new Date();
    trintaDias.setDate(hoje.getDate() + 30);

    this.produtosVencendo = products.filter(p => {
      const dataVencimento = new Date(p.dataDeVencimento);
      return dataVencimento >= hoje && dataVencimento <= trintaDias;
    }).length;

    this.baixoEstoque = products.filter(p => p.quantidade < 10).length;

    // Conta categorias únicas com produtos
    const categorias = new Set(products.map(p => p.categoria?.nome).filter(n => n));
    this.categoriasAtivas = categorias.size;
  }

  updateCharts(products: Product[]): void {
    // Bar Chart Data
    const categoryCounts: { [key: string]: number } = {};
    products.forEach(p => {
      if (p.categoria && p.categoria.nome) {
        categoryCounts[p.categoria.nome] = (categoryCounts[p.categoria.nome] || 0) + 1;
      }
    });

    this.barChartLabels = Object.keys(categoryCounts);
    this.barChartData[0].data = Object.values(categoryCounts);

    // Pie Chart Data
    // Note: This logic is simple; a product could be both low stock and expiring. 
    // For visualization let's prioritize 'Expiring' > 'Low Stock' > 'Normal'

    let expiringCount = 0;
    let lowStockCount = 0;
    let normalCount = 0;

    const hoje = new Date();
    const trintaDias = new Date();
    trintaDias.setDate(hoje.getDate() + 30);

    products.forEach(p => {
      const vencimento = new Date(p.dataDeVencimento);
      if (vencimento >= hoje && vencimento <= trintaDias) {
        expiringCount++;
      } else if (p.quantidade < 10) {
        lowStockCount++;
      } else {
        normalCount++;
      }
    });

    this.pieChartData = [normalCount, lowStockCount, expiringCount];
  }
}
