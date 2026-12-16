package main

import (
	"context"
	"errors"
	"fmt"
	tempmail "github.com/tempmail-here/tempmail-go"
	"os"
	"time"
)

type page = tempmail.Page[tempmail.Summary]

func count(fetch func(string) (*page, error)) (int, bool, error) {
	before, total := "", 0
	for i := 0; i < 2; i++ {
		p, err := fetch(before)
		if err != nil {
			return 0, false, err
		}
		total += len(p.Items)
		if p.Next == nil {
			return total, false, nil
		}
		before = *p.Next
	}
	return total, true, nil
}
func sample(before string) (*page, error) {
	next, ok := map[string]string{"": "26", "26": "1"}[before]
	if !ok {
		return nil, errors.New("unexpected cursor")
	}
	return &page{Items: make([]tempmail.Summary, 25), Next: &next}, nil
}
func run() error {
	fetch := sample
	if len(os.Args) == 2 && os.Args[1] == "--live" {
		c, err := tempmail.New(os.Getenv("TEMPMAIL_KEY"))
		if err != nil {
			return err
		}
		defer c.Close()
		ctx, cancel := context.WithTimeout(context.Background(), 20*time.Second)
		defer cancel()
		fetch = func(before string) (*page, error) { return c.ListMessages(ctx, os.Getenv("TEMPMAIL_INBOX_ID"), before) }
	} else if len(os.Args) != 1 {
		return errors.New("expected no arguments or --live")
	}
	total, more, err := count(fetch)
	if err != nil {
		return err
	}
	suffix := ""
	if more {
		suffix = "+"
	}
	fmt.Printf("%d%s messages\n", total, suffix)
	return nil
}
func main() {
	if err := run(); err != nil {
		fmt.Fprintln(os.Stderr, err)
		os.Exit(1)
	}
}
