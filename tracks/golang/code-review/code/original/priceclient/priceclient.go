package priceclient

import (
	"context"
	"encoding/json"
	"net/http"
)

type Client struct {
	Base string
	HTTP *http.Client
}

func (c *Client) Price(ctx context.Context, sku string) (int64, error) {
	response, err := c.HTTP.Get(c.Base + "/price?sku=" + sku)
	if err != nil {
		return 0, err
	}

	var body struct {
		price int64
		Price int64
	}
	json.NewDecoder(response.Body).Decode(&body)
	return body.Price, nil
}
