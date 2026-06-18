import { FineType } from "../enum/fineType";

export interface Fine {
  id: number;
  fineNo: string;
  fineDate: Date;
  fineType: FineType;
  vehicleRegNo: string;
  vehicleDriverName: string;
  customerName: string;
}

// Shape returned by the API, before fineDate is parsed into a Date.
export type FineResponse = Omit<Fine, "fineDate"> & { fineDate: string };

export interface FineFilters {
  // "YYYY-MM-DD" as produced by Mantine's DatePickerInput, or null for no filter.
  fineDate: string | null;
  fineType: FineType | null;
  vehicleRegNo: string;
}
