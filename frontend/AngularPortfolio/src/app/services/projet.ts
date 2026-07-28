import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, shareReplay } from 'rxjs';
import { UtilisateurDto } from '../models/dto/utilisateur.dto';

@Injectable({
  providedIn: 'root',
})
export class Projet {
  private http = inject(HttpClient)
  getPortfolio() : Observable<UtilisateurDto>{
    return this.http.get<UtilisateurDto>('http://localhost:5000/api/Portfolio').pipe(shareReplay(1));
  }
}
