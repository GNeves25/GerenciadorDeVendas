import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Categoria } from '../../product/product.model';
import { CategoryService } from '../category.service';

@Component({
    selector: 'app-category-delete',
    templateUrl: './category-delete.component.html',
    styleUrls: ['./category-delete.component.css']
})
export class CategoryDeleteComponent implements OnInit {

    categoria: Categoria = {
        nome: ''
    }

    constructor(
        private categoryService: CategoryService,
        private router: Router,
        private route: ActivatedRoute
    ) { }

    ngOnInit(): void {
        const id = +this.route.snapshot.paramMap.get('id')!;
        this.categoryService.readById(id).subscribe(categoria => {
            this.categoria = categoria;
        });
    }

    deleteCategory(): void {
        this.categoryService.delete(this.categoria.codigo!).subscribe(() => {
            this.categoryService.showMessage('Categoria excluída com sucesso!');
            this.router.navigate(['/categories']);
        });
    }

    cancel(): void {
        this.router.navigate(['/categories']);
    }
}
