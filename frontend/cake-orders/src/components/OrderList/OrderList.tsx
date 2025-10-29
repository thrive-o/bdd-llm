import { Stack, Table, Text, Title } from "@mantine/core";
import { useGetOrderList } from "../../hooks/useGetOrderList/useGetOrderList";

export function OrderList() {
  const { orders, loading, error } = useGetOrderList();

  if (loading) {
    return <Text>Caricamento...</Text>;
  }

  if (error) {
    return <Text c="red">Errore nel caricamento degli ordini</Text>;
  }

  if (orders.length === 0) {
    return (
      <Stack>
        <Title order={2}>I tuoi ordini</Title>
        <Text>Non hai ordini recenti</Text>
      </Stack>
    );
  }

  return (
    <Stack>
      <Title order={2}>I tuoi ordini</Title>
      <Table>
        <Table.Thead>
          <Table.Tr>
            <Table.Th>Numero ordine</Table.Th>
            <Table.Th>Data</Table.Th>
            <Table.Th>Totale</Table.Th>
          </Table.Tr>
        </Table.Thead>
        <Table.Tbody>
          {orders.map((order) => (
            <Table.Tr key={order.orderNumber}>
              <Table.Td>{order.orderNumber}</Table.Td>
              <Table.Td>
                {new Date(order.date).toLocaleDateString("it-IT")}
              </Table.Td>
              <Table.Td>€ {order.totalAmount.toFixed(2)}</Table.Td>
            </Table.Tr>
          ))}
        </Table.Tbody>
      </Table>
    </Stack>
  );
}
