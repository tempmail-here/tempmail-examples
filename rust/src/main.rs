use std::{env, process::ExitCode};
use tempmail_here::{Client, Error};

async fn count(
    mut fetch: impl AsyncFnMut(Option<&str>) -> Result<(usize, Option<String>), Error>,
) -> Result<(usize, bool), Error> {
    let mut before = None;
    let mut total = 0;
    for _ in 0..2 {
        let (size, next) = fetch(before.as_deref()).await?;
        total += size;
        before = next;
        if before.is_none() {
            break;
        }
    }
    Ok((total, before.is_some()))
}

async fn sample(before: Option<&str>) -> Result<(usize, Option<String>), Error> {
    match before {
        None => Ok((25, Some("26".into()))),
        Some("26") => Ok((25, Some("1".into()))),
        _ => Err(Error::InvalidInput),
    }
}

async fn run() -> Result<(usize, bool), Box<dyn std::error::Error>> {
    match env::args().skip(1).collect::<Vec<_>>().as_slice() {
        [] => Ok(count(sample).await?),
        [flag] if flag == "--live" => {
            let inbox = env::var("TEMPMAIL_INBOX_ID")?;
            let client = Client::new(&env::var("TEMPMAIL_KEY")?)?;
            Ok(count(async |before| {
                let page = client.list_messages(&inbox, before).await?;
                Ok((page.items.len(), page.next))
            })
            .await?)
        }
        _ => Err("Expected no arguments or --live".into()),
    }
}

#[tokio::main(flavor = "current_thread")]
async fn main() -> ExitCode {
    match run().await {
        Ok((total, more)) => {
            println!("{total}{} messages", if more { "+" } else { "" });
            ExitCode::SUCCESS
        }
        Err(error) => {
            eprintln!("{error}");
            ExitCode::FAILURE
        }
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[tokio::test]
    async fn stops_at_two_pages() {
        assert_eq!(count(sample).await.unwrap(), (50, true));
    }

    #[tokio::test]
    async fn stops_at_terminal_cursor() {
        let result = count(async |before| {
            assert!(before.is_none());
            Ok((3, None))
        })
        .await;
        assert_eq!(result.unwrap(), (3, false));
    }
}
