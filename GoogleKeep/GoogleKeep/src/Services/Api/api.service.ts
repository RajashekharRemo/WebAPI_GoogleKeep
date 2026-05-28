import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { restUrl } from '../../restUrl';

@Injectable({
  providedIn: 'root'
})
export class ApiService {

  constructor(private http: HttpClient) { }

  public apiUrl: restUrl = new restUrl();


  async callApi(method: string, endpoint: string, data?: any): Promise<any> {
    const url = this.apiUrl + endpoint;

    switch (method.toUpperCase()) {
      case 'GET':
        return await firstValueFrom(this.http.get(url));//not this way i want toPromise way
      case 'POST':
        return await firstValueFrom(this.http.post(url, data));
      case 'PUT':
        return await firstValueFrom(this.http.put(url, data));
      case 'DELETE':
        return await firstValueFrom(this.http.delete(url));
      default:
        throw new Error('Invalid HTTP method');
    }
  }

  // async getBindings() {
  //   const requestObj = {
  //     P_INPUT: '',
  //     P_TYPE: ''
  //   };

  //   try {
  //    const response = await this.apiService.callApi('POST', 'PKG_QUOTATION/SP_GET_BINDINGS', requestObj);

  //     console.log('API Response:', response);

  //   } catch (error) {
  //     console.error('Error:', error);
  //   }
  // }
  
}
