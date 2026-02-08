import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { Product, Categoria } from '../product.model';
import { ProductService } from '../product.service';
import { CategoryService } from '../../category/category.service';

@Component({
  selector: 'app-product-create',
  templateUrl: './product-create.component.html',
  styleUrls: ['./product-create.component.css']
})
export class ProductCreateComponent implements OnInit {

  produto: Product = {
    nome: "",
    quantidade: 0,
    dataDeVencimento: new Date(),
    categoriaId: 0
  };

  categorias: Categoria[] = [];

  constructor(
    private productService: ProductService,
    private categoryService: CategoryService,
    private router: Router) { }

  ngOnInit(): void {
    this.categoryService.read().subscribe(categorias => {
      this.categorias = categorias;
    })
  }

  createProduct(): void {
    this.productService.create(this.produto).subscribe(() => {
      this.productService.showMessage('Produto criado!')
      this.router.navigate(['/products'])
    })
  }

  cancel(): void {
    this.router.navigate(['/products'])
  }
}
