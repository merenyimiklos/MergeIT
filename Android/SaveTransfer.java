package hu.mergeit.storage;

import android.content.ContentResolver;
import android.net.Uri;
import java.io.*;

public final class SaveTransfer {
    private volatile int state;
    private byte[] result;

    public int status() { return state; }
    public byte[] content() { return result; }

    public void start(ContentResolver resolver, Uri uri, byte[] payload, int limit) {
        new Thread(() -> {
            try {
                if (payload != null) {
                    try (OutputStream out = resolver.openOutputStream(uri, "wt")) {
                        if (out == null) throw new IOException();
                        out.write(payload);
                        out.flush();
                    }
                } else {
                    try (InputStream in = resolver.openInputStream(uri)) {
                        if (in == null) throw new IOException();
                        ByteArrayOutputStream data = new ByteArrayOutputStream();
                        byte[] chunk = new byte[4096];
                        int n;
                        while ((n = in.read(chunk)) != -1) {
                            if (data.size() + n > limit) throw new IOException();
                            data.write(chunk, 0, n);
                        }
                        result = data.toByteArray();
                    }
                }
                state = 1;
            } catch (Exception e) {
                android.util.Log.w("MergeIT", "Transfer failed: " + e.getClass().getSimpleName());
                state = -1;
            }
        }, "MergeIT-document").start();
    }
}
