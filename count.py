"""Count up to two pages. Run with --live only for an authorized inbox."""
import asyncio
import os
import sys
from types import SimpleNamespace

from tempmail_here import ApiError, Client


async def count(fetch):
    before = None
    total = 0
    for _ in range(2):
        page = await fetch(before)
        total += len(page.items)
        before = page.next
        if before is None:
            break
    return total, before is not None


async def sample(before):
    return {
        None: SimpleNamespace(items=range(25), next="26"),
        "26": SimpleNamespace(items=range(25), next="1"),
    }[before]


async def main():
    if sys.argv[1:] == ["--live"]:
        box = os.environ["TEMPMAIL_INBOX_ID"]
        async with Client() as client:
            result = await count(lambda cursor: client.list_messages(box, before=cursor))
    elif not sys.argv[1:]:
        result = await count(sample)
    else:
        raise SystemExit("Expected no arguments or --live")
    total, more = result
    print(f"{total}{'+' if more else ''} messages")


if __name__ == "__main__":
    try:
        asyncio.run(main())
    except ApiError as e:
        raise SystemExit(f"{e.status} {e.code}") from None
