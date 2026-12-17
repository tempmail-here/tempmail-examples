# TempMail.here examples

Count messages in an authorized test inbox without fetching email bodies. These seven read-only examples stop after two pages, even when a third page is available. They print only a count. The default run uses synthetic pages, requires no credentials and consumes no quota.

[Developer Center](https://tempmail.here/docs/) · [API contract](https://github.com/tempmail-here/tempmail-api) · [TempMail.here](https://tempmail.here/)

## Try a language

Clone this repository and your chosen SDK into sibling directories. The commands use local SDK checkouts. Start **each** setup below inside tempmail-examples. The offline output should be `50+ messages`. The plus sign means a cursor remains.

### Python 3.11+

```sh
git clone https://github.com/tempmail-here/tempmail-python.git ../tempmail-python
python3 -m venv .venv
.venv/bin/python -m pip install ../tempmail-python
.venv/bin/python count.py
```

### Node.js 22+

```sh
git clone https://github.com/tempmail-here/tempmail-node.git ../tempmail-node
npm ci --prefix ../tempmail-node
npm ci --ignore-scripts
node count.mjs
```

### PHP 8.2+ with Composer and cURL

```sh
git clone https://github.com/tempmail-here/tempmail-php.git ../tempmail-php
composer install --working-dir=../tempmail-php
php count.php
```

### Go 1.23+

```sh
git clone https://github.com/tempmail-here/tempmail-go.git ../tempmail-go
(cd go && go run .)
```

### Java 17+ and Maven 3.9+

```sh
git clone https://github.com/tempmail-here/tempmail-java.git ../tempmail-java
mvn -B -f ../tempmail-java/pom.xml install
mvn -B -f java/pom.xml package
java -jar java/target/count.jar
```

### .NET 8 SDK

```sh
git clone https://github.com/tempmail-here/tempmail-dotnet.git ../tempmail-dotnet
dotnet run --project dotnet
```

### Rust with stable Cargo and edition 2024

```sh
git clone https://github.com/tempmail-here/tempmail-rust.git ../tempmail-rust
cargo run --quiet --locked --manifest-path rust/Cargo.toml
```

## Use a real inbox

Only for an inbox you control, set TEMPMAIL_KEY to a [Premium read-only key](https://tempmail.here/account/api-keys/) in your server's secret manager. Set TEMPMAIL_INBOX_ID to the decimal inbox ID. Append `-- --live` for Cargo or dotnet. For the other languages append `--live` to the run command, inside the parentheses for Go. This connects to the public API. Each successful page costs one monthly call, even if empty. One execution spends at most two. Requests also count toward the shared 10-per-minute limit.

The first page has no cursor. Every additional page uses the preceding next value as before. Results follow receipt order. Concurrent deliveries and deletions may change totals. On 429 stop and respect Retry-After or check the account reset. Never log credentials, subjects, original messages or verification codes.

## More recipes

- [Python: download an original message](https://github.com/tempmail-here/tempmail-python/blob/main/examples/inbox.py)
- [JavaScript: read details and retrieve EML](https://github.com/tempmail-here/tempmail-node/blob/main/examples/inbox.mjs)
- [PHP: handle an empty inbox](https://github.com/tempmail-here/tempmail-php/blob/main/examples/inbox.php)
- [Go: poll within a request budget](https://github.com/tempmail-here/tempmail-go#read-the-next-message)

CI checks each example against a reviewed SDK commit. When the SDK changes, update its checkout revision and rerun the offline checks. Follow the [contribution guide](https://github.com/tempmail-here/.github/blob/main/CONTRIBUTING.md). Contact support@tempmail.here privately for account help.

[MIT License](LICENSE)
