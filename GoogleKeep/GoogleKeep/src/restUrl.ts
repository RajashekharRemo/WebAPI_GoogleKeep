import { Injectable } from "@angular/core";

@Injectable()
export class restUrl{

    public baseUrl:string = "https://localhost:7133/api/";
    public isLocal:boolean = true;
}
