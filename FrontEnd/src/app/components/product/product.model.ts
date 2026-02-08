export interface Product {
    codigo?: number
    nome: string
    quantidade: number
    dataDeVencimento: Date
    categoriaId: number
    categoria?: Categoria
}

export interface Categoria {
    codigo?: number;
    nome: string;
}