import { Pipe, PipeTransform } from '@angular/core';

type DateOnlyFormat = 'long' | 'short' | 'month';

const DATE_FORMATS: Record<DateOnlyFormat, Intl.DateTimeFormatOptions> = {
  long: {
    weekday: 'long',
    month: 'short',
    day: 'numeric',
    year: 'numeric',
    timeZone: 'UTC',
  },
  short: {
    month: 'short',
    day: 'numeric',
    year: 'numeric',
    timeZone: 'UTC',
  },
  month: {
    month: 'long',
    year: 'numeric',
    timeZone: 'UTC',
  },
};

@Pipe({
  name: 'dateOnly',
  standalone: true,
})
export class DateOnlyPipe implements PipeTransform {
  transform(value: string, format: DateOnlyFormat = 'short'): string {
    const dateParts = /^(\d{4})-(\d{2})-(\d{2})$/.exec(value);
    if (!dateParts) {
      return value;
    }

    const year = Number(dateParts[1]);
    const month = Number(dateParts[2]);
    const day = Number(dateParts[3]);
    const utcDate = new Date(Date.UTC(year, month - 1, day));

    if (
      utcDate.getUTCFullYear() !== year ||
      utcDate.getUTCMonth() !== month - 1 ||
      utcDate.getUTCDate() !== day
    ) {
      return value;
    }

    return new Intl.DateTimeFormat('en-US', DATE_FORMATS[format]).format(utcDate);
  }
}
