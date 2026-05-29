import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MovieServices } from '../../Services/movie-services';

@Component({
  selector: 'app-movie-component',
  imports: [FormsModule, CommonModule],
  templateUrl: './movie-component.html',
  styleUrl: './movie-component.css',
})
export class MovieComponent {
  baseURL: string = "https://localhost:7179/api/";
  constructor(public httpClient: HttpClient, private movieService: MovieServices) {
  }
  title = 'Movies';
  searchText: string = "";
  movieList: any[] = [];
  //movieList2 = signal<any[]>([]);
  ngOnInit() {
    //this.getMovies();
    //this.getMoviesWithService();
  }

  getMovies(): void {
    const postData = { searchText: this.searchText };
    this.httpClient.post<any>(this.baseURL + 'Movie/GetMoviesList', postData)
      .subscribe(data => {
        this.movieList = data.response;
        console.log(this.movieList);
      });
  }

  getMoviesWithService(): void {
    const postData = { searchText: this.searchText };
    this.movieService.getMoviesData(postData).subscribe({
      next: (data : any) => {
        this.movieList = data.response;
        //this.movieList2.set(data.response);
      },
      error: (err) => {
        console.error(err);
      }
    });
  }

  getMoviesWithService2(): void {
    const postData = { searchText: this.searchText };
    this.movieService.getMoviesData(postData).subscribe(results => {
      this.movieList = results.response;
    });
  }



}
