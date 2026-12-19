import { TestBed } from '@angular/core/testing';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { describe, expect, it, vi } from 'vitest';
import { RoomFormDialog } from './room-form-dialog';
import { RoomDetails } from './models/room.models';

describe('RoomFormDialog', () => {
  it('does not submit invalid room details', () => {
    const dialogRef = { close: vi.fn() };
    TestBed.configureTestingModule({
      imports: [RoomFormDialog],
      providers: [
        { provide: MAT_DIALOG_DATA, useValue: null },
        { provide: MatDialogRef, useValue: dialogRef },
      ],
    });

    const fixture = TestBed.createComponent(RoomFormDialog);
    fixture.componentInstance.form.patchValue({ roomNumber: '   ', capacity: 0 });
    fixture.componentInstance.save();

    expect(fixture.componentInstance.form.invalid).toBe(true);
    expect(dialogRef.close).not.toHaveBeenCalled();
  });

  it('trims room numbers and returns validated room details', () => {
    const dialogRef = { close: vi.fn() };
    TestBed.configureTestingModule({
      imports: [RoomFormDialog],
      providers: [
        { provide: MAT_DIALOG_DATA, useValue: null },
        { provide: MatDialogRef, useValue: dialogRef },
      ],
    });

    const fixture = TestBed.createComponent(RoomFormDialog);
    fixture.componentInstance.form.setValue({
      roomNumber: '  204  ',
      type: 'Suite',
      capacity: 3,
      pricePerNight: 225,
    });
    fixture.componentInstance.save();

    expect(dialogRef.close).toHaveBeenCalledWith({
      roomNumber: '204',
      type: 'Suite',
      capacity: 3,
      pricePerNight: 225,
    } satisfies RoomDetails);
  });
});
