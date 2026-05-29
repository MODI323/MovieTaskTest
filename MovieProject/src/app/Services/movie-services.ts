import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { catchError, Observable, retry, throwError, timeout } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class MovieServices {
  baseURL: string = "https://localhost:7179/api/";
  constructor(private http: HttpClient) { }

  getMoviesData1(data: any): Observable<any> {
    return this.http.post<any>(this.baseURL + 'Movie/GetMoviesList', data);
  }

  getMoviesData(data: any): Observable<any> {    
    return this.http.post<any>(this.baseURL + 'Movie/GetMoviesList', data).pipe(timeout(1000), retry(2),
      catchError(error => {
        if (error.name === 'TimeoutError') {
          console.error('Request timed out');
          return throwError(() => new Error('Request took too long. Please try again.'));
        }
        return throwError(() => error);
      })
    );
  }

}
