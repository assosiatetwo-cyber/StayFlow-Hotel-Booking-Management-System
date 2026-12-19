import { FormControl, FormGroup } from '@angular/forms';
import { describe, expect, it } from 'vitest';
import { bookingDateRangeValidator } from './booking-date-range.validator';

describe('bookingDateRangeValidator', () => {
  it('rejects a check-in end date earlier than the start date', () => {
    const form = createDateFilter();
    form.setValue({ checkInFrom: '2026-07-15', checkInTo: '2026-07-14' });

    expect(form.hasError('checkInRange')).toBe(true);
  });

  it('allows equal boundaries and open-ended filters', () => {
    const form = createDateFilter();
    form.setValue({ checkInFrom: '2026-07-15', checkInTo: '2026-07-15' });
    expect(form.valid).toBe(true);

    form.setValue({ checkInFrom: '2026-07-15', checkInTo: '' });
    expect(form.valid).toBe(true);
  });
});

function createDateFilter(): FormGroup {
  return new FormGroup(
    {
      checkInFrom: new FormControl('', { nonNullable: true }),
      checkInTo: new FormControl('', { nonNullable: true }),
    },
    { validators: bookingDateRangeValidator },
  );
}
