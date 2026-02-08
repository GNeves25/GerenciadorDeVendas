import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Categoria } from '../../product/product.model';
import { CategoryService } from '../category.service';

@Component({
    selector: 'app-category-update',
    templateUrl: './category-update.component.html',
    styleUrls: ['./category-update.component.css']
})
export class CategoryUpdateComponent implements OnInit {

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

    updateCategory(): void {
        this.categoryService.update(this.categoria).subscribe(() => {
            this.categoryService.showMessage('Categoria atualizada com sucesso!');
            this.router.navigate(['/categories']);
        });
    }

    cancel(): void {
        this.router.navigate(['/categories']);
    }
}
