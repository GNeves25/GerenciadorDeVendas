import { Component, OnInit } from '@angular/core';
import { ProductService } from 'src/app/components/product/product.service';
import { CategoryService } from 'src/app/components/category/category.service';
import jsPDF from 'jspdf';
import 'jspdf-autotable';

@Component({
  selector: 'app-reports',
  templateUrl: './reports.component.html',
  styleUrls: ['./reports.component.css']
})
export class ReportsComponent implements OnInit {

  constructor(
    private productService: ProductService,
    private categoryService: CategoryService
  ) { }

  ngOnInit(): void {
  }

  exportProductsPDF(): void {
    this.productService.read().subscribe(products => {
      const doc = new jsPDF();

      doc.setFontSize(18);
      doc.text('Relatório de Produtos', 14, 22);
      doc.setFontSize(11);
      doc.setTextColor(100);

      const date = new Date().toLocaleDateString('pt-BR');
      doc.text(`Data de emissão: ${date}`, 14, 30);

      const tableData = products.map(p => [
        p.codigo || '',
        p.nome,
        p.quantidade,
        p.categoria?.nome || 'N/A'
      ]);

      (doc as any).autoTable({
        head: [['Cód.', 'Nome', 'Qtd', 'Categoria']],
        body: tableData,
        startY: 40,
        theme: 'grid',
        headStyles: { fillColor: [63, 81, 181] } // Header color matching app
      });

      doc.save('relatorio-produtos.pdf');
    });
  }

  exportCategoriesPDF(): void {
    this.categoryService.read().subscribe(categories => {
      const doc = new jsPDF();

      doc.setFontSize(18);
      doc.text('Relatório de Categorias', 14, 22);
      doc.setFontSize(11);
      doc.setTextColor(100);

      const date = new Date().toLocaleDateString('pt-BR');
      doc.text(`Data de emissão: ${date}`, 14, 30);

      const tableData = categories.map(c => [
        c.codigo || '',
        c.nome
      ]);

      (doc as any).autoTable({
        head: [['Código', 'Nome']],
        body: tableData,
        startY: 40,
        theme: 'grid',
        headStyles: { fillColor: [63, 81, 181] }
      });

      doc.save('relatorio-categorias.pdf');
    });
  }

  exportProductsXML(): void {
    this.productService.read().subscribe(products => {
      let xml = '<?xml version="1.0" encoding="UTF-8"?>\n<produtos>\n';

      products.forEach(p => {
        xml += '  <produto>\n';
        xml += `    <codigo>${p.codigo || ''}</codigo>\n`;
        xml += `    <nome>${p.nome}</nome>\n`;
        xml += `    <quantidade>${p.quantidade}</quantidade>\n`;
        xml += `    <categoria>${p.categoria?.nome || ''}</categoria>\n`;
        xml += '  </produto>\n';
      });

      xml += '</produtos>';
      this.downloadFile(xml, 'relatorio-produtos.xml', 'text/xml');
    });
  }

  exportCategoriesXML(): void {
    this.categoryService.read().subscribe(categories => {
      let xml = '<?xml version="1.0" encoding="UTF-8"?>\n<categorias>\n';

      categories.forEach(c => {
        xml += '  <categoria>\n';
        xml += `    <codigo>${c.codigo || ''}</codigo>\n`;
        xml += `    <nome>${c.nome}</nome>\n`;
        xml += '  </categoria>\n';
      });

      xml += '</categorias>';
      this.downloadFile(xml, 'relatorio-categorias.xml', 'text/xml');
    });
  }

  private downloadFile(data: string, filename: string, type: string): void {
    const blob = new Blob([data], { type: type });
    const url = window.URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = filename;
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
    window.URL.revokeObjectURL(url);
  }
}
