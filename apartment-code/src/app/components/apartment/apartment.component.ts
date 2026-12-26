import { Component, OnInit } from '@angular/core';
import { ApartmentService } from '../../services/apartment.service';
import { ApartmentInfo } from '../../../../Model/ApartmentInfo.model';
import { CommonModule, DATE_PIPE_DEFAULT_OPTIONS } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

@Component({
  selector: 'app-apartment',
  standalone: true,
  imports: [CommonModule,ReactiveFormsModule],
  templateUrl: './apartment.component.html',
  styleUrl: './apartment.component.css'
})
export class ApartmentComponent implements OnInit {
apartmentForm!: FormGroup;

showModal: boolean = false;
   Apartments: ApartmentInfo[]=[]

  constructor(private apartmentService: ApartmentService, private fb: FormBuilder) {}

    
  ngOnInit():void
  {
   this.LoadApartment();
   this.createForm();
  }

  LoadApartment() {
    this.apartmentService.getApartment().subscribe({
      next: (response) => {
        this.Apartments = response;
        console.log('Apartments:', response);
      },
      error: (error) => {
        console.error('Error fetching apartments:', error);
      }


    })

  }
  openAddModal(): void {
  this.apartmentForm.reset({
    apartmentName: '',
    city: '',
    address: '',
    monthlyRent: '',
    description: '',
    isActive: true
  });

  this.showModal = true;
}

closeModal(): void {
  this.showModal = false;
}
createForm(): void {

  this.apartmentForm = this.fb.group({

    title: ['', Validators.required],

    disc: ['', Validators.required],
    city: ['', Validators.required],
    address: ['', Validators.required],

    rent: ['', [
      Validators.required,
      Validators.min(1)
    ]],

   
    isActive: [true]

  });

}

saveApartment(): void {

  if (this.apartmentForm.invalid) {
    this.apartmentForm.markAllAsTouched();
    return;
  }

  const apartment = {
    apartmentId: 0,
    createDate:new Date(),
    ...this.apartmentForm.value
  };

  this.apartmentService.SaveApartment(apartment).subscribe({

    next: (response) => {

      alert('Apartment saved successfully!');

      this.closeModal();

      this.LoadApartment();

    },

    error: (error) => {
      console.error('Error saving apartment:', error);
      alert('Error while saving apartment');
    }

  });

}
}
