import here.tempmail.ApiException;
import here.tempmail.TempMail;
import java.io.IOException;
import java.util.Collections;

public class Count {
    @FunctionalInterface
    interface Fetch {
        TempMail.Page<?> page(String before) throws IOException, InterruptedException;
    }

    static String count(Fetch fetch) throws IOException, InterruptedException {
        String before = null;
        int total = 0;
        for (int i = 0; i < 2; i++) {
            var page = fetch.page(before);
            total += page.items().size();
            before = page.next();
            if (before == null) break;
        }
        return total + (before == null ? "" : "+") + " messages";
    }

    static TempMail.Page<?> sample(String before) {
        if (before != null && !"26".equals(before)) throw new IllegalArgumentException("Unexpected cursor");
        return new TempMail.Page<>(null, Collections.nCopies(25, 0), before == null ? "26" : "1");
    }

    public static void main(String[] args) throws IOException, InterruptedException {
        try {
            if (args.length == 0) {
                System.out.println(count(Count::sample));
            } else if (args.length == 1 && "--live".equals(args[0])) {
                String inbox = System.getenv("TEMPMAIL_INBOX_ID");
                var client = new TempMail(System.getenv("TEMPMAIL_KEY"));
                System.out.println(count(before -> client.listMessages(inbox, before)));
            } else {
                System.err.println("Expected no arguments or --live");
                System.exit(1);
            }
        } catch (ApiException e) {
            System.err.println(e.status() + " " + e.code());
            System.exit(1);
        }
    }
}
