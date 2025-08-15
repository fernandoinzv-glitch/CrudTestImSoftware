import { HttpClient } from "@angular/common/http";
import { User } from "../models/user";
import { CrudService } from "./base/crud-service";
import { Injectable } from "@angular/core";
@Injectable({
  providedIn: 'root'
})
export class UserService extends CrudService<User> {
 
  public readonly url = "https://localhost:7247/api/users";
  constructor(http: HttpClient) {
    super(http);
  }

}
