public class TextToSpeechEntry
{
    public int id;
    public string created_at;
    public string updated_at;
    public int board_id;
    public string phrase_text;
    public string started_at;
    public bool requested;
    public string completed_at;
    public string failed_at;
    public int retry_count;
    public bool? flagged;
    public int? sound_id;
    public Sound sound;
    public Board board;
}

public class Sound
{
    public int id;
    public string created_at;
    public string updated_at;
    public string sound_transcript;
    public int board_id;

    //public ? sound_order;

    public int sound_hits;
    public int sound_downloads;
    public int? sound_bitrate;
    public int? sound_filesize;
    public bool sound_rendered;
    public bool sound_s3;
    public int? sound_duration;
    public bool sound_waveform;
    public bool sound_fingerprinted;
    public int sound_tweet_not_sent;
    public bool sound_profanity;
    public string sound_file_url;
    public bool sound_file_pitch;
    public string link;
    public string sound_waveform_url;
    public string download_url;
}

public class Board
{
    public int id;
    public string board_title;
    public string board_description;
    public int board_hits;
    public int board_sounds_hits;

    //public ? board_image_description_status;
    //public ? board_image_description;
    //public ? board_nsfw;

    public int tts_engine_id;
    public bool board_tts_has_sample;
    public bool board_disabled;
    public string created_at;
    public string updated_at;
    public string board_tts_title;
    public string board_image_url_if_exists;
    public string board_thumbnail_url_if_exists;
    public string board_thumbnail_webp_url_if_exists;
    public string board_medium_thumbnail_webp_url_if_exists;
    public string board_medium_thumbnail_url_if_exists;
    public string link;
    public string board_recommend_sort;
    public bool board_is_tts;
    public bool board_is_ugc;
    public string board_image_alt_text;
}
