import { Component, inject } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { Hotel, HotelDetails } from './models/hotel.models';

@Component({
  selector: 'app-hotel-form-dialog',
  standalone: true,
  imports: [
    MatButtonModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    ReactiveFormsModule,
  ],
  templateUrl: './hotel-form-dialog.html',
  styleUrl: './hotel-form-dialog.scss',
})
export class HotelFormDialog {
  private readonly data = inject<Hotel | null>(MAT_DIALOG_DATA);
  private readonly dialogRef =
    inject<MatDialogRef<HotelFormDialog, HotelDetails | undefined>>(MatDialogRef);

  readonly isEditing = this.data !== null;
  readonly form = new FormGroup({
    name: new FormControl(this.data?.name ?? '', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(200), Validators.pattern(/\S/)],
    }),
    location: new FormControl(this.data?.location ?? '', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(300), Validators.pattern(/\S/)],
    }),
    description: new FormControl(this.data?.description ?? '', {
      nonNullable: true,
      validators: [Validators.maxLength(2000)],
    }),
  });

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const values = this.form.getRawValue();
    this.dialogRef.close({
      name: values.name.trim(),
      location: values.location.trim(),
      description: values.description.trim() || null,
    });
  }
}
