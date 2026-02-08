import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Observable } from 'rxjs';
import { Categoria } from '../product/product.model';

@Injectable({
    providedIn: 'root'
})
export class CategoryService {

    baseUrl = 'http://localhost:5000/api/categoria';

    constructor(private snackBar: MatSnackBar, private http: HttpClient) { }

    showMessage(msg: string, isError: boolean = false): void {
        this.snackBar.open(msg, 'X', {
            duration: 3000,
            horizontalPosition: "right",
            verticalPosition: "top",
            panelClass: isError ? ['msg-error'] : ['msg-success']
        })
    }

    create(categoria: Categoria): Observable<Categoria> {
        return this.http.post<Categoria>(this.baseUrl, categoria);
    }

    read(): Observable<Categoria[]> {
        return this.http.get<Categoria[]>(this.baseUrl);
    }

    readById(id: number): Observable<Categoria> {
        const url = `${this.baseUrl}/${id}`;
        return this.http.get<Categoria>(url);
    }

    update(categoria: Categoria): Observable<Categoria> {
        const url = `${this.baseUrl}/${categoria.codigo}`;
        return this.http.put<Categoria>(url, categoria);
    }

    delete(id: number): Observable<Categoria> {
        const url = `${this.baseUrl}/${id}`;
        return this.http.delete<Categoria>(url);
    }
}
