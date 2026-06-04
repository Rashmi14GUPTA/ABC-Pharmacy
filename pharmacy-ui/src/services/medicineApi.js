import axios from "axios";

const api = axios.create({
  baseURL: "https://localhost:44328/api",
});

export const getMedicines = async (search = "") => {
  const response = await api.get(
    `/Medicines${search ? `?search=${search}` : ""}`,
  );

  return response.data;
};

export const addMedicine = async (medicine) => {
  const response = await api.post("/Medicines", medicine);

  return response.data;
};

export const getSales = async () => {
  const response = await api.get("/Sales");
  return response.data;
};

export const sellMedicine = async (payload) => {
  const response = await api.post("/Sales", payload);
  return response.data;
};
