import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { Categoria } from '../../product/product.model';
import { CategoryService } from '../category.service';

@Component({
    selector: 'app-category-create',
    templateUrl: './category-create.component.html',
    styleUrls: ['./category-create.component.css']
})
export class CategoryCreateComponent implements OnInit {

    categoria: Categoria = {
        nome: ''
    }

    constructor(private categoryService: CategoryService, private router: Router) { }

    ngOnInit(): void {
    }

    createCategory(): void {
        this.categoryService.create(this.categoria).subscribe(() => {
            this.categoryService.showMessage('Categoria criada com sucesso!')
            this.router.navigate(['/categories'])
        })
    }

    cancel(): void {
        this.router.navigate(['/categories'])
    }
}
