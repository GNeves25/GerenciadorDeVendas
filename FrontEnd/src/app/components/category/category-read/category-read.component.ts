import { Component, OnInit, ViewChild } from '@angular/core';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { Categoria } from '../../product/product.model';
import { CategoryService } from '../category.service';

@Component({
    selector: 'app-category-read',
    templateUrl: './category-read.component.html',
    styleUrls: ['./category-read.component.css']
})
export class CategoryReadComponent implements OnInit {

    categorias: Categoria[] = [];
    dataSource = new MatTableDataSource<Categoria>([]);
    displayedColumns = ['codigo', 'nome', 'acao'];

    @ViewChild(MatSort) sort!: MatSort;
    @ViewChild(MatPaginator) paginator!: MatPaginator;

    constructor(private categoryService: CategoryService) { }

    ngOnInit(): void {
        this.categoryService.read().subscribe(categorias => {
            this.categorias = categorias;
            this.dataSource.data = categorias;
            this.dataSource.sort = this.sort;
            this.dataSource.paginator = this.paginator;
        });
    }
}
