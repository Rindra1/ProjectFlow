import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, shareReplay } from 'rxjs';
import { UtilisateurDto } from '../models/dto/utilisateur.dto';
import { ProjectFlowDto } from '../models/dto/project-flow.dto';

@Injectable({
  providedIn: 'root',
})

export class PortfolioService {
  private http = inject(HttpClient)
  //portfolio$ = this.http.get<UtilisateurDto>('http://localhost:5000/api/Portfolio').pipe(shareReplay(1));
  portfolio$ = this.http.get<UtilisateurDto>('https://rindra-dotnet-developer.onrender.com/api/Portfolio').pipe(shareReplay(1));
  public UploadFile(file : File) : Observable<ProjectFlowDto[]>{
    const formData = new FormData();
    formData.append('formFile',file);
    return this.http.post<ProjectFlowDto[]>('https://localhost:7286/api/ProjectFlow',formData).pipe(shareReplay(1));
  }
  
}
