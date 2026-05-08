import { Component } from '@angular/core';

import { CommonModule } from '@angular/common';

import { FormsModule } from '@angular/forms';

import { HttpClient, HttpClientModule } from '@angular/common/http';

@Component({
  selector: 'app-search',

  standalone: true,

  imports: [
    CommonModule,
    FormsModule,
    HttpClientModule
  ],

  templateUrl: './search.component.html',

  styleUrl: './search.component.css'
})
export class SearchComponent {

  query: string = '';

  results: any[] = [];

  constructor(private http: HttpClient) {}

  search() {

    this.http.get<any[]>(
      `https://localhost:7084/api/Search?query=${this.query}`
    )
    .subscribe(data => {

      this.results = data;

    });

  }

  updateVisit(id: number) {

  this.http.put(
    `https://localhost:7084/api/search/visit/${id}`,
    {}
  )
  .subscribe(() => {

    console.log('Visit Updated');

  });

}

}
