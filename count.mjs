import { Client, ApiError } from "@tempmail-here/sdk";

async function count(fetchPage) {
  let before;
  let total = 0;
  for (let i = 0; i < 2; i++) {
    const page = await fetchPage(before);
    total += page.items.length;
    before = page.next;
    if (before === null) break;
  }
  return { total, more: before !== null };
}

function sample(before) {
  if (before === undefined) return { items: Array(25), next: "26" };
  if (before === "26") return { items: Array(25), next: "1" };
  throw new Error("Unexpected cursor");
}

try {
  let fetchPage = sample;
  if (process.argv.length === 3 && process.argv[2] === "--live") {
    const client = new Client();
    const box = process.env.TEMPMAIL_INBOX_ID;
    fetchPage = (before) => client.listMessages(box, { before });
  } else if (process.argv.length !== 2) {
    throw new Error("Expected no arguments or --live");
  }
  const { total, more } = await count(fetchPage);
  console.log(total + (more ? "+" : "") + " messages");
} catch (error) {
  if (!(error instanceof ApiError)) throw error;
  console.error(error.status, error.code);
  process.exitCode = 1;
}
