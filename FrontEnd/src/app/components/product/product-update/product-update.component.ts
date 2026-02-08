import { ActivatedRoute, Router } from '@angular/router';
import { ProductService } from './../product.service';
import { Component, OnInit } from '@angular/core';
import { Product, Categoria } from '../product.model';
import { CategoryService } from '../../category/category.service';

@Component({
  selector: 'app-product-update',
  templateUrl: './product-update.component.html',
  styleUrls: ['./product-update.component.css']
})
export class ProductUpdateComponent implements OnInit {
  produto: Product = {
    nome: '',
    quantidade: 0,
    dataDeVencimento: new Date(),
    categoriaId: 0
  };

  categorias: Categoria[] = [];

  constructor(
    private productService: ProductService,
    private categoryService: CategoryService,
    private router: Router,
    private route: ActivatedRoute) { }

  ngOnInit(): void {
    const id = +this.route.snapshot.paramMap.get('id')!;
    this.productService.readById(id).subscribe(produto => {
      this.produto = produto;

    });
    this.categoryService.read().subscribe(categorias => {
      this.categorias = categorias;
    });
  }

  updateProduct(): void {
    this.productService.update(this.produto).subscribe(() => {
      this.productService.showMessage('Produto atualizado com sucesso');
      this.router.navigate(['/products'])
    });
  }

  cancel(): void {
    this.router.navigate(['/products'])
  }

}
