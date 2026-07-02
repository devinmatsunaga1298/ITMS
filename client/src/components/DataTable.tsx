// src/components/DataTable.tsx
import { useQuery } from "@tanstack/react-query";
import { api } from "../api/client";
import { useState } from "react";

interface Column<T> { key: keyof T & string; header: string; render?: (row: T) => React.ReactNode; }
interface Props<T> { endpoint: string; columns: Column<T>[]; queryKey: string; }

export function DataTable<T extends { id: string }>({ endpoint, columns, queryKey }: Props<T>) {
  const [page, setPage] = useState(1);
  const [sortBy, setSortBy] = useState<string>();
  const [sortDir, setSortDir] = useState<"asc" | "desc">("asc");

  const { data, isLoading } = useQuery({
    queryKey: [queryKey, page, sortBy, sortDir],
    queryFn: async () => {
      const res = await api.get(endpoint, { params: { page, pageSize: 25, sortBy, sortDir } });
      return res.data as { items: T[]; totalCount: number; totalPages: number };
    },
  });

  if (isLoading) return <p>Loading…</p>;

  return (
    <div>
      <table>
        <thead>
          <tr>{columns.map((c) => (
            <th key={c.key} onClick={() => {
              setSortBy(c.key);
              setSortDir((d) => (sortBy === c.key && d === "asc" ? "desc" : "asc"));
            }}>{c.header}</th>
          ))}</tr>
        </thead>
        <tbody>
          {data?.items.map((row) => (
            <tr key={row.id}>
              {columns.map((c) => <td key={c.key}>{c.render ? c.render(row) : String(row[c.key])}</td>)}
            </tr>
          ))}
        </tbody>
      </table>
      <div>
        <button disabled={page <= 1} onClick={() => setPage((p) => p - 1)}>Prev</button>
        <span> {page} / {data?.totalPages} </span>
        <button disabled={page >= (data?.totalPages ?? 1)} onClick={() => setPage((p) => p + 1)}>Next</button>
      </div>
    </div>
  );
}