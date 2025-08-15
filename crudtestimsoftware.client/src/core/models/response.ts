export interface IResponse<T = {}> {
  exception: unknown;
  isValid: boolean;
  message: string;
  resultEntity: T;
  statusCode: string;
  totalItems: number;
}
