import { Component, OnInit, ViewChild } from '@angular/core';
import { UserService } from '../../../core/services/user-service';
import { User } from '../../../core/models/user';
import { Pagination } from '../../../core/models/pagination';
import { IResponse } from '../../../core/models/response';
import { UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-user-list',
  templateUrl: './user-list.component.html',
  styleUrls: ['./user-list.component.css']
})
export class UserListComponent implements OnInit {
  form!: UntypedFormGroup;
  messageSuccess: string = "";
  pagination: Pagination = { sortOrder: 'ASC', sortField: 'ID', pageNumber: 1, pageRecords: 10 }
  @ViewChild("modal", { static: false }) modal!: any;
  users!: User[]
  showSpinner: boolean = true;
  submitted: boolean = false;
  headerText: string = "Create User";
  totalRecords!: number;
  selectedUser: User = {} as User;
  itemsPerPage = [10, 20, 30, 50];
  isUpdate = false;
  constructor(private readonly userService: UserService,
    private readonly modalService: NgbModal,
    private readonly formBuilder: UntypedFormBuilder) {

  }

  ngOnInit(): void {
    this.initForm();
    this.getData();
  }
  initForm() {
    this.form = this.formBuilder.group({
      name: [this.selectedUser.name ?? null, [Validators.required, Validators.pattern(/^[a-zA-Z ]+$/)]],
      email: [this.selectedUser.email ?? null, [Validators.required, Validators.email]],
      age: [this.selectedUser.age ?? null, [Validators.required, Validators.pattern(/^\d+$/)]]
    })
  }
  getData() {
    this.showSpinner = true;
    this.userService.getPage(<Pagination>{
      sortOrder: "ASC",
      pageNumber: this.pagination.pageNumber,
      pageRecords: this.pagination.pageRecords,
      sortField: "ID"
    }).subscribe((data: IResponse<any>) => {
      console.log(data.resultEntity.values);
      this.users = data.resultEntity.values
      this.totalRecords = data.resultEntity.totalCount
      this.showSpinner = false;
      console.log(this.totalRecords)
    })
  }
  onSuccess() {
    Swal.fire({
      title: this.messageSuccess,
      icon: 'success',
      timer: 2000,
      timerProgressBar: true,
    });
  }
  create() {
    this.submitted = true;
    if (this.form.invalid) {
      return;
    }
    this.userService.create(<User>{
      age: this.form.value.age,
      email: this.form.value.email,
      name: this.form.value.name
    }).subscribe((data: IResponse<User>) => {
      this.messageSuccess = "The user was created successfully";

      this.modalService.dismissAll();
      this.onSuccess()
      this.getData();
    })
    this.submitted = false;
  }
  onChangePageRecords() {
    this.pagination.pageNumber = 1;
    this.getData();
  }
  update() {
    this.submitted = true;
    if (this.form.invalid) {
      return;
    }
    this.userService.update(this.selectedUser.id, this.form.value).subscribe((data: IResponse<User>) => {
      this.modalService.dismissAll();
      this.messageSuccess = "The user was updated succesfully";
      this.onSuccess();
      this.getData();

    })
    this.submitted = false;
  }

  onClickOpenModal(isUpdate?: boolean, id?: number): void {
    this.isUpdate = isUpdate ?? false;
    this.headerText = "Create User";
    if (id) {
      this.headerText = "Update User";
      this.selectedUser = this.users.find(x => x.id == id)!;
      this.initForm();
    }
    else
      this.form.reset()
    this.modalService.open(this.modal, { size: 'lg', windowClass: 'fade zoomIn', centered: true, backdrop: 'static' });
  }
  delete(id: number) {
    this.userService.delete(id).subscribe((data: IResponse<{}>) => {
      console.log(data);
      this.messageSuccess = "The user was deleted successsfully";
      this.onSuccess();
      this.getData();
    })
  }
  public _getErrorMessagesForControl(control: any): string[] {
    return Object.keys(control.errors as object)?.map(errorKeyItem => {
      switch (errorKeyItem) {
        case "required": return "This field is required";
        case "pattern": return "Value does not match the pattern";
        case "min": return "Number less than acceptable";
        case "minlength": return "Text with less characters than acceptable";
        case "max": return "Number greater than acceptable";
        case "maxlength": return "Text with more characters than acceptable";
        case "email": return "Value does not match an email address";
        default: return "";
      }
    });
  }
}
