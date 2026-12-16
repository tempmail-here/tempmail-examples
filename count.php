<?php
declare(strict_types=1);

use TempMailHere\{ApiError, Client};

require __DIR__ . '/../tempmail-php/vendor/autoload.php';

function countMessages(callable $fetchPage): array
{
    $before = null;
    $total = 0;
    for ($i = 0; $i < 2; $i++) {
        $page = $fetchPage($before);
        $total += count($page->items);
        $before = $page->next;
        if ($before === null) {
            break;
        }
    }
    return [$total, $before !== null];
}

function sample(?string $before): object
{
    $next = match ($before) { null => '26', '26' => '1' };
    return (object) ['items' => range(1, 25), 'next' => $next];
}

try {
    $fetchPage = 'sample';
    if ($argc === 2 && $argv[1] === '--live') {
        $client = new Client();
        $box = (string)getenv('TEMPMAIL_INBOX_ID');
        $fetchPage = fn ($before) => $client->listMessages($box, $before);
    } elseif ($argc !== 1) {
        throw new InvalidArgumentException('Expected no arguments or --live');
    }
    [$total, $more] = countMessages($fetchPage);
    echo $total, $more ? '+' : '', ' messages', PHP_EOL;
} catch (ApiError $e) {
    fwrite(STDERR, "$e->status $e->error\n");
    exit(1);
}
