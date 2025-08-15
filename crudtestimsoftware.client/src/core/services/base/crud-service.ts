import { HttpClient } from "@angular/common/http";
import { Observable } from "rxjs";
import { IResponse } from "../../models/response";
import { Pagination } from "../../models/pagination";

export abstract class CrudService<TEntity> {
  public abstract url: string;

  protected constructor(private http: HttpClient) {

  }
  public get(id: number | string): Observable<TEntity > {
    return this.http.get<TEntity>(`${this.url}/${id}`)
  }

  public create(item: TEntity): Observable<IResponse<TEntity>> {
    return this.http.post<IResponse<TEntity>>(`${this.url}/create`, item);
  }

  public update(id: number | string, item: TEntity): Observable<IResponse<TEntity>> {
     return this.http.put<IResponse<TEntity>>(`${this.url}/${id}`, item)   
  }

  public delete(id: number | string) {
     return this.http.delete<IResponse>(`${this.url}/${id}`)
  }
  public getPage(pagination: Pagination): Observable<IResponse<TEntity[]>> {
    let url = this.url + "/page";

    url += '?PageRecords=' + pagination.pageRecords + '&';
    url += 'PageNumber=' + pagination.pageNumber;

    if (pagination.sortOrder)
      url += '&SortOrder=' + pagination.sortOrder
    if (pagination.sortField)
      url += '&SortColumn=' + pagination.sortField
      return this.http.get<IResponse<TEntity[]>>(`${url}`)
  }
}
