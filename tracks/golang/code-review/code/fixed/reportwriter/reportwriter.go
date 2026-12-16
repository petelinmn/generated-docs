package reportwriter

import (
	"encoding/csv"
	"errors"
	"io"
)

func Write(out io.WriteCloser, rows [][]string) (err error) {
	defer func() {
		err = errors.Join(err, out.Close())
	}()

	w := csv.NewWriter(out)
	for _, row := range rows {
		if err := w.Write(row); err != nil {
			return err
		}
	}
	w.Flush()
	return w.Error()
}
