import { TestBed } from '@angular/core/testing';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { describe, expect, it, vi } from 'vitest';
import { HotelFormDialog } from './hotel-form-dialog';
import { HotelDetails } from './models/hotel.models';

describe('HotelFormDialog', () => {
  it('keeps the dialog open when required hotel details are blank', () => {
    const dialogRef = { close: vi.fn() };
    TestBed.configureTestingModule({
      imports: [HotelFormDialog],
      providers: [
        { provide: MAT_DIALOG_DATA, useValue: null },
        { provide: MatDialogRef, useValue: dialogRef },
      ],
    });

    const fixture = TestBed.createComponent(HotelFormDialog);
    fixture.componentInstance.save();

    expect(fixture.componentInstance.form.invalid).toBe(true);
    expect(dialogRef.close).not.toHaveBeenCalled();
  });

  it('trims hotel details and submits an empty description as null', () => {
    const dialogRef = { close: vi.fn() };
    TestBed.configureTestingModule({
      imports: [HotelFormDialog],
      providers: [
        { provide: MAT_DIALOG_DATA, useValue: null },
        { provide: MatDialogRef, useValue: dialogRef },
      ],
    });

    const fixture = TestBed.createComponent(HotelFormDialog);
    fixture.componentInstance.form.setValue({
      name: '  Harbor House  ',
      location: '  Seattle  ',
      description: '   ',
    });
    fixture.componentInstance.save();

    expect(dialogRef.close).toHaveBeenCalledWith({
      name: 'Harbor House',
      location: 'Seattle',
      description: null,
    } satisfies HotelDetails);
  });
});
