import { Component } from '@angular/core';
import { ApiService } from '../../../Services/Api/api.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss'
})
export class LoginComponent {

  loginObj: any = {
    email: "",
    password: ""
  }

  password = false;

  constructor(private httpService: ApiService, private router: Router) {

  }
  ngOnInit(): void {

  }

  passwordToggle() {
    this.password = !this.password;
  }

  async loginProcess() {

    try {
      const response = await this.httpService.callApi('POST', 'Payment/PayDummy', this.loginObj);

      console.log('API Response:', response);
      if (response.result) {
        alert("Login Success");
        localStorage.setItem('token', response.user.token)
        localStorage.setItem('id', response.user.id)
        localStorage.setItem('first_name', response.user.first_name)
        this.router.navigate(['dashboard/notes-component']);
        //this.user.user = response.user;

      }
    } catch (error) {
      console.error('Error:', error);
    }
  }

}
