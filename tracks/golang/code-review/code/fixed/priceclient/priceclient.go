package priceclient

import (
	"context"
	"encoding/json"
	"fmt"
	"io"
	"net/http"
	"net/url"
)

type Client struct {
	Base string
	HTTP *http.Client
}

func (c *Client) Price(ctx context.Context, sku string) (int64, error) {
	address := c.Base + "/price?" + url.Values{"sku": {sku}}.Encode()
	request, err := http.NewRequestWithContext(ctx, http.MethodGet, address, nil)
	if err != nil {
		return 0, err
	}
	response, err := c.HTTP.Do(request)
	if err != nil {
		return 0, err
	}
	defer func() {
		io.Copy(io.Discard, io.LimitReader(response.Body, 4096))
		response.Body.Close()
	}()

	if response.StatusCode != http.StatusOK {
		return 0, fmt.Errorf("price %q: status %d", sku, response.StatusCode)
	}
	var body struct {
		Price *int64 `json:"price"`
	}
	if err := json.NewDecoder(response.Body).Decode(&body); err != nil {
		return 0, fmt.Errorf("price %q: %w", sku, err)
	}
	if body.Price == nil {
		return 0, fmt.Errorf("price %q: no price in the response", sku)
	}
	return *body.Price, nil
}
