import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export const roomFilterRangeValidator: ValidatorFn = (
  control: AbstractControl,
): ValidationErrors | null => {
  const minimumCapacity = control.get('minimumCapacity')?.value;
  const maximumCapacity = control.get('maximumCapacity')?.value;
  const minimumPrice = control.get('minimumPrice')?.value;
  const maximumPrice = control.get('maximumPrice')?.value;
  const errors: ValidationErrors = {};

  if (
    typeof minimumCapacity === 'number' &&
    typeof maximumCapacity === 'number' &&
    maximumCapacity < minimumCapacity
  ) {
    errors['capacityRange'] = true;
  }

  if (
    typeof minimumPrice === 'number' &&
    typeof maximumPrice === 'number' &&
    maximumPrice < minimumPrice
  ) {
    errors['priceRange'] = true;
  }

  return Object.keys(errors).length > 0 ? errors : null;
};
