import { Component, inject } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { Room, RoomDetails, RoomType } from './models/room.models';

export const ROOM_TYPES: readonly RoomType[] = ['Single', 'Double', 'Twin', 'Suite', 'Family'];

@Component({
  selector: 'app-room-form-dialog',
  standalone: true,
  imports: [
    MatButtonModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    ReactiveFormsModule,
  ],
  templateUrl: './room-form-dialog.html',
  styleUrl: './room-form-dialog.scss',
})
export class RoomFormDialog {
  private readonly data = inject<Room | null>(MAT_DIALOG_DATA);
  private readonly dialogRef =
    inject<MatDialogRef<RoomFormDialog, RoomDetails | undefined>>(MatDialogRef);

  readonly roomTypes = ROOM_TYPES;
  readonly isEditing = this.data !== null;
  readonly form = new FormGroup({
    roomNumber: new FormControl(this.data?.roomNumber ?? '', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(20), Validators.pattern(/\S/)],
    }),
    type: new FormControl<RoomType>(this.data?.type ?? 'Single', {
      nonNullable: true,
      validators: [Validators.required],
    }),
    capacity: new FormControl(this.data?.capacity ?? 1, {
      nonNullable: true,
      validators: [Validators.required, Validators.min(1)],
    }),
    pricePerNight: new FormControl(this.data?.pricePerNight ?? 0.01, {
      nonNullable: true,
      validators: [Validators.required, Validators.min(0.01)],
    }),
  });

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const values = this.form.getRawValue();
    this.dialogRef.close({
      roomNumber: values.roomNumber.trim(),
      type: values.type,
      capacity: values.capacity,
      pricePerNight: values.pricePerNight,
    });
  }
}
