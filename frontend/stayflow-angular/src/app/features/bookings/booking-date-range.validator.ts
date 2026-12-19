import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export const bookingDateRangeValidator: ValidatorFn = (
  control: AbstractControl,
): ValidationErrors | null => {
  const checkInFrom = control.get('checkInFrom')?.value;
  const checkInTo = control.get('checkInTo')?.value;

  if (
    typeof checkInFrom === 'string' &&
    typeof checkInTo === 'string' &&
    checkInFrom &&
    checkInTo &&
    checkInTo < checkInFrom
  ) {
    return { checkInRange: true };
  }

  return null;
};
