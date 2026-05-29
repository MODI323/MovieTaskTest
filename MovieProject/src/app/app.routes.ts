import { Routes } from '@angular/router';
import { MovieComponent } from './Components/movie-component/movie-component';
import { HomeComponent } from './Components/home-component/home-component';

export const routes: Routes = [
    {
        path:'',
        component:HomeComponent
    },
    {
        path:'movie',
        component:MovieComponent
    }
];
