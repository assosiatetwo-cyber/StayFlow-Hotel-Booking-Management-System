import { FormControl, FormGroup } from '@angular/forms';
import { describe, expect, it } from 'vitest';
import { roomFilterRangeValidator } from './room-filter.validator';

describe('roomFilterRangeValidator', () => {
  it('rejects inverted capacity and nightly-price ranges', () => {
    const form = createFilterForm();
    form.setValue({
      minimumCapacity: 3,
      maximumCapacity: 2,
      minimumPrice: 250,
      maximumPrice: 150,
    });

    expect(form.hasError('capacityRange')).toBe(true);
    expect(form.hasError('priceRange')).toBe(true);
  });

  it('allows open-ended ranges and equal boundaries', () => {
    const form = createFilterForm();
    form.setValue({
      minimumCapacity: 2,
      maximumCapacity: 2,
      minimumPrice: 150,
      maximumPrice: null,
    });

    expect(form.valid).toBe(true);
  });
});

function createFilterForm(): FormGroup {
  return new FormGroup(
    {
      minimumCapacity: new FormControl<number | null>(null),
      maximumCapacity: new FormControl<number | null>(null),
      minimumPrice: new FormControl<number | null>(null),
      maximumPrice: new FormControl<number | null>(null),
    },
    { validators: roomFilterRangeValidator },
  );
}
