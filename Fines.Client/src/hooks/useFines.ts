import { useEffect, useState } from "react";
import { Fine, FineFilters, FineResponse } from "../types/fine";

const API_URL = "http://localhost:5200/api";

function buildQueryString(filters: FineFilters): string {
  const params = new URLSearchParams();

  if (filters.fineDate) {
    params.set("fineDate", filters.fineDate);
  }
  if (filters.fineType !== null) {
    params.set("fineType", String(filters.fineType));
  }
  const vehicleRegNo = filters.vehicleRegNo.trim();
  if (vehicleRegNo) {
    params.set("vehicleRegNo", vehicleRegNo);
  }

  const query = params.toString();
  return query ? `?${query}` : "";
}

// Surface the API's ProblemDetails message rather than discarding the body.
async function readErrorMessage(response: Response): Promise<string> {
  try {
    const problem = await response.json();
    if (problem && typeof problem.detail === "string") return problem.detail;
    if (problem && typeof problem.title === "string") return problem.title;
  } catch {
    // Body was not JSON ProblemDetails; fall back to the status text below.
  }
  return response.statusText || "Request failed";
}

export function useFines(filters: FineFilters) {
  const [fines, setFines] = useState<Fine[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const queryString = buildQueryString(filters);

  useEffect(() => {
    const controller = new AbortController();

    const fetchFines = async () => {
      setLoading(true);
      setError(null);

      try {
        const response = await fetch(`${API_URL}/fines${queryString}`, {
          signal: controller.signal,
        });

        if (!response.ok) {
          throw new Error(await readErrorMessage(response));
        }

        const raw: FineResponse[] = await response.json();
        setFines(
          raw.map((fine) => ({
            ...fine,
            fineDate: new Date(fine.fineDate),
          }))
        );
        setLoading(false);
      } catch (err) {
        // The request was superseded by a newer one; the newer request now
        // owns the loading/error state, so leave it untouched.
        if (err instanceof DOMException && err.name === "AbortError") {
          return;
        }
        console.error(err);
        setError(err instanceof Error ? err.message : "Failed to fetch fines");
        setLoading(false);
      }
    };

    fetchFines();

    return () => controller.abort();
  }, [queryString]);

  return { fines, loading, error };
}
