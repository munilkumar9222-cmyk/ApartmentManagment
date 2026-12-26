import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApartmentInfo } from '../../../Model/ApartmentInfo.model';

@Injectable({
  providedIn: 'root'
})
export class ApartmentService {

    private apiUrl = 'https://localhost:44366/api/Apartment';

  constructor(private http: HttpClient) {



   }

   public getApartment() :Observable<ApartmentInfo[]>
   {
     return this.http.get<ApartmentInfo[]>(this.apiUrl+"/GetAll")
   }

    public SaveApartment(ap:ApartmentInfo) :Observable<any>
   {
     return this.http.post<any>(this.apiUrl+"/Save",ap);
   }
}
