
import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';

import { CalendarService } from '../../services/calendar.service';
import {
  CalendarDay,
  CalendarDayDetails,
  CalendarResponse
} from '../../models/calendar.model';

interface CalendarCell {
  date: string;
  dayNumber: number;
  data: CalendarDay | null;
}

@Component({
  selector: 'app-admin-calendar',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './admin-calendar.component.html',
  styleUrl: './admin-calendar.component.css'
})
export class AdminCalendarComponent implements OnInit {
  private readonly calendarService = inject(CalendarService);

  currentDate = new Date();
  year = this.currentDate.getFullYear();
  month = this.currentDate.getMonth() + 1;

  websites: CalendarResponse['websites'] = [];
  selectedWebsiteId: number | undefined;

  calendarCells: CalendarCell[] = [];
  dayDetails: CalendarDayDetails | null = null;
  selectedDate: string | null = null;

  loading = false;
  detailsLoading = false;
  errorMessage = '';

  readonly weekdays = ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'];

  ngOnInit(): void {
    this.loadCalendar();
  }

  get monthName(): string {
    return new Date(this.year, this.month - 1, 1)
      .toLocaleString('en-IN', { month: 'long' });
  }

  loadCalendar(): void {
    this.loading = true;
    this.errorMessage = '';
    this.dayDetails = null;
    this.selectedDate = null;

    this.calendarService
      .getCalendar(this.year, this.month, this.selectedWebsiteId)
      .subscribe({
        next: (response) => {
          this.websites = response.websites;
          this.buildCalendar(response.days);
          this.loading = false;
        },
        error: (error) => {
          console.error('Calendar loading failed:', error);
          this.errorMessage = 'Unable to load calendar data. Please try again.';
          this.loading = false;
        }
      });
  }

  private buildCalendar(days: CalendarDay[]): void {
    const firstDay = new Date(this.year, this.month - 1, 1).getDay();
    const totalDays = new Date(this.year, this.month, 0).getDate();

    const daysMap = new Map<string, CalendarDay>();

    for (const day of days) {
      daysMap.set(day.date.substring(0, 10), day);
    }

    const cells: CalendarCell[] = [];

    for (let i = 0; i < firstDay; i++) {
      cells.push({
        date: '',
        dayNumber: 0,
        data: null
      });
    }

    for (let day = 1; day <= totalDays; day++) {
      const date = this.formatDate(this.year, this.month, day);

      cells.push({
        date,
        dayNumber: day,
        data: daysMap.get(date) ?? null
      });
    }

    this.calendarCells = cells;
  }

  private formatDate(year: number, month: number, day: number): string {
    const mm = String(month).padStart(2, '0');
    const dd = String(day).padStart(2, '0');
    return `${year}-${mm}-${dd}`;
  }

  previousMonth(): void {
    if (this.month === 1) {
      this.month = 12;
      this.year--;
    } else {
      this.month--;
    }

    this.loadCalendar();
  }

  nextMonth(): void {
    if (this.month === 12) {
      this.month = 1;
      this.year++;
    } else {
      this.month++;
    }

    this.loadCalendar();
  }

  goToToday(): void {
    this.currentDate = new Date();
    this.year = this.currentDate.getFullYear();
    this.month = this.currentDate.getMonth() + 1;
    this.loadCalendar();
  }

  onWebsiteChange(event: Event): void {
    const value = (event.target as HTMLSelectElement).value;

    this.selectedWebsiteId = value ? Number(value) : undefined;
    this.loadCalendar();
  }

  selectDay(cell: CalendarCell): void {
    if (!cell.date) {
      return;
    }

    this.selectedDate = cell.date;
    this.dayDetails = null;
    this.detailsLoading = true;

    this.calendarService
      .getDayDetails(cell.date, this.selectedWebsiteId)
      .subscribe({
        next: (details) => {
          this.dayDetails = details;
          this.detailsLoading = false;
        },
        error: (error) => {
          console.error('Day details loading failed:', error);
          this.errorMessage = 'Unable to load details for this date.';
          this.detailsLoading = false;
        }
      });
  }

  getStatusClass(day: CalendarDay | null): string {
    if (!day || day.totalChecks === 0) {
      return 'no-data';
    }

    if (day.uptimePercentage === 100) {
      return 'status-good';
    }

    if (day.uptimePercentage === 0) {
      return 'status-bad';
    }

    return 'status-warning';
  }

  closeDayDetails(): void {
    this.selectedDate = null;
    this.dayDetails = null;
  }
}
