import { RouterModule, Routes } from '@angular/router';
import { LoginComponent } from './Pages/login/login.component';
import { NgModule } from '@angular/core';
import { ForgetEmailComponent } from './Pages/forget-email/forget-email.component';
import { ResetPasswordComponent } from './Pages/reset-password/reset-password.component';
import { SignUpComponent } from './Pages/sign-up/sign-up.component';

export const routes: Routes = [
    { path: '', component: LoginComponent },
    { path: "forget-email", component: ForgetEmailComponent },
    { path: "reset-password", component: ResetPasswordComponent },
    { path: "create-account", component: SignUpComponent },

];

@NgModule({
    imports: [RouterModule.forRoot(routes)],
    exports: [RouterModule]
})
export class AppRoutingModule { }
