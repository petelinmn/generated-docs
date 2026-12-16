package reportwriter

import (
	"bufio"
	"io"
	"strings"
)

func Write(out io.WriteCloser, rows [][]string) (err error) {
	defer out.Close()

	w := bufio.NewWriter(out)
	defer w.Flush()

	for _, row := range rows {
		_, err := w.WriteString(strings.Join(row, ",") + "\n")
		if err != nil {
			break
		}
	}
	return err
}
